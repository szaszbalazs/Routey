using Routey_Backend.Logic.DTO;
using Routey_Backend.Logic.Interfaces;
using System.Text.Json.Nodes;

namespace Routey_Backend.Logic
{
    public class RouteOptimizationLogic : IRouteOptimizationLogic
    {
        private readonly HttpClient _httpClient;
        private string? _otpGraphqlUrl;

        public RouteOptimizationLogic(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _otpGraphqlUrl = Environment.GetOTPUrl();
        }

        public async Task<List<JsonObject>> GetOptimizedRoutesAsync(PlanRequestDTO request)
        {
            var strictVars = CreateVariables(request, request.WalkSpeed, request.MaxWalkDistance, 1200);
            var relaxedVars = CreateVariables(request, request.WalkSpeed, request.MaxWalkDistance * 1.5, 600);
            var fastVars = CreateVariables(request, 1.6, request.MaxWalkDistance * 2, 1800);

            var task1 = FetchFromOtpAsync(strictVars);
            var task2 = FetchFromOtpAsync(relaxedVars);
            var task3 = FetchFromOtpAsync(fastVars);

            await Task.WhenAll(task1, task2, task3);

            var allItineraries = new List<JsonObject>();
            allItineraries.AddRange(task1.Result);
            allItineraries.AddRange(task2.Result);
            allItineraries.AddRange(task3.Result);

            if (!allItineraries.Any()) return new List<JsonObject>();

            var uniqueItineraries = allItineraries
                .GroupBy(i => new
                {
                    Duration = i["duration"]?.GetValue<int>(),
                    Walk = i["walkDistance"]?.GetValue<double>()
                })
                .Select(g => g.First())
                .ToList();

            var paretoFront = ApplyParetoOptimization(uniqueItineraries);

            ScoreAndColorRoutes(paretoFront, request);

            return paretoFront
                .OrderBy(i => i["penaltyScore"]?.GetValue<int>())
                .Take(5)
                .ToList();
        }
        public async Task<JsonObject> SearchStopsAsync(string searchQuery)
        {
            var query = @"
                query SearchStops($searchQuery: String) {
                    stops(name: $searchQuery) {
                        gtfsId name lat lon desc wheelchairBoarding
                        routes { shortName color textColor }
                    }
                }";

            var payload = new { query = query, variables = new { searchQuery = searchQuery } };
            var response = await _httpClient.PostAsJsonAsync(_otpGraphqlUrl, payload);

            if (!response.IsSuccessStatusCode) return new JsonObject();

            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonNode.Parse(jsonString)?.AsObject() ?? new JsonObject();
        }

        public async Task<JsonObject> GetTripDelayAsync(string tripId)
        {
            var query = @"
                query GetTripDelay($tripId: String!) {
                    trip(id: $tripId) {
                        id
                        stoptimes {
                            stop { name }
                            departureDelay
                            arrivalDelay
                            realtimeState
                        }
                    }
                }";

            var payload = new { query = query, variables = new { tripId = tripId } };
            var response = await _httpClient.PostAsJsonAsync(_otpGraphqlUrl, payload);

            if (!response.IsSuccessStatusCode) return new JsonObject();

            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonNode.Parse(jsonString)?.AsObject() ?? new JsonObject();
        }

        private List<JsonObject> ApplyParetoOptimization(List<JsonObject> routes)
        {
            var paretoFront = new List<JsonObject>();

            for (int i = 0; i < routes.Count; i++)
            {
                bool isDominated = false;
                var routeA = routes[i];

                double durA = routeA["duration"]?.GetValue<int>() ?? 0;
                double walkA = routeA["walkDistance"]?.GetValue<double>() ?? 0;

                var legsA = routeA["legs"]?.AsArray();
                int transfersA = Math.Max(0, (legsA?.Count(l => l["mode"]?.GetValue<string>() != "WALK") ?? 1) - 1);

                for (int j = 0; j < routes.Count; j++)
                {
                    if (i == j) continue;

                    var routeB = routes[j];
                    double durB = routeB["duration"]?.GetValue<int>() ?? 0;
                    double walkB = routeB["walkDistance"]?.GetValue<double>() ?? 0;
                    var legsB = routeB["legs"]?.AsArray();
                    int transfersB = Math.Max(0, (legsB?.Count(l => l["mode"]?.GetValue<string>() != "WALK") ?? 1) - 1);

                    bool isB_BetterOrEqual = durB <= durA && walkB <= walkA && transfersB <= transfersA;
                    bool isB_StrictlyBetter = durB < durA || walkB < walkA || transfersB < transfersA;

                    if (isB_BetterOrEqual && isB_StrictlyBetter)
                    {
                        isDominated = true;
                        break;
                    }
                }

                if (!isDominated)
                {
                    paretoFront.Add(routeA);
                }
            }

            return paretoFront;
        }
        private void ScoreAndColorRoutes(List<JsonObject> routes, PlanRequestDTO request)
        {
            foreach (var route in routes)
            {
                int penalty = 0;

                double walk = route["walkDistance"]?.GetValue<double>() ?? 0;
                var legs = route["legs"]?.AsArray();
                int transfers = Math.Max(0, (legs?.Count(l => l["mode"]?.GetValue<string>() != "WALK") ?? 1) - 1);

                if (walk > request.MaxWalkDistance) penalty += 2;
                if (transfers > request.MaxTransfers) penalty += (transfers - request.MaxTransfers);

                string colorCode;
                if (penalty == 0) colorCode = "GREEN";
                else if (penalty <= 2) colorCode = "YELLOW";
                else colorCode = "RED";

                route["penaltyScore"] = penalty;
                route["matchColor"] = colorCode;
            }
        }

        private async Task<List<JsonObject>> FetchFromOtpAsync(object variables)
        {
            var query = @"
                query PlanRoute(
                $fromLat: Float!, $fromLon: Float!, 
                $toLat: Float!, $toLon: Float!, 
                $date: String!, $time: String!, 
                $arriveBy: Boolean!,
                $wheelchair: Boolean!, 
                $transferPenalty: Int!, 
                $numItineraries: Int!,
                $walkReluctance: Float!,
                $maxWalkDistance: Float!,
                $walkSpeed: Float!
                ) {
                plan(
                    from: { lat: $fromLat, lon: $fromLon }
                    to: { lat: $toLat, lon: $toLon }
                    date: $date
                    time: $time
                    arriveBy: $arriveBy
                    numItineraries: $numItineraries
                    wheelchair: $wheelchair
                    transferPenalty: $transferPenalty
                    walkReluctance: $walkReluctance
                    maxWalkDistance: $maxWalkDistance
                    walkSpeed: $walkSpeed
                ) {
                    itineraries {
                    duration startTime endTime walkDistance
                    legs {
                        mode startTime endTime duration distance
                        realTime departureDelay arrivalDelay
                        trip { gtfsId }
                        from { name lat lon stop { code } }
                        to { name lat lon stop { code } }
                        route { shortName longName color textColor }
                        legGeometry { points }
                    }
                    }
                }
                }";

            var payload = new { query = query, variables = variables };
            var response = await _httpClient.PostAsJsonAsync(_otpGraphqlUrl, payload);

            if (!response.IsSuccessStatusCode) return new List<JsonObject>();

            var jsonString = await response.Content.ReadAsStringAsync();
            var jsonNode = JsonNode.Parse(jsonString);

            var itineraries = jsonNode?["data"]?["plan"]?["itineraries"]?.AsArray();

            var result = new List<JsonObject>();
            if (itineraries != null)
            {
                foreach (var item in itineraries)
                {
                    result.Add(item.AsObject());
                }
            }
            return result;
        }

        private object CreateVariables(PlanRequestDTO req, double speed, double maxWalk, int penalty)
        {
            return new
            {
                fromLat = req.FromLat,
                fromLon = req.FromLon,
                toLat = req.ToLat,
                toLon = req.ToLon,
                date = req.Date,
                time = req.Time,
                arriveBy = req.ArriveBy,
                wheelchair = req.Wheelchair,
                transferPenalty = penalty,
                numItineraries = 10,
                walkReluctance = 10.0,
                maxWalkDistance = maxWalk,
                walkSpeed = speed
            };
        }
    }
}
