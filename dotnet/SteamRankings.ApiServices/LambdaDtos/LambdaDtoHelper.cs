using System;
using System.Collections.Generic;
using System.Text;

namespace SteamRankings.LambdaDtos
{
    public static class LambdaDtoHelper
    {
        public static ApiDtos.ApiRequestDto ConvertRequest(LambdaRequestDto lambdaDto)
        {
            // Convert enum
            LambdaRequestPayloadDto requestPayload = lambdaDto?.Payload;
            if (requestPayload == null)
            {
                throw new ArgumentException("Request is missing payload.");
            }

            // Convert enum
            if (string.IsNullOrEmpty(requestPayload.RequestType))
            {
                throw new ArgumentException("Request type must be valid.");
            }
            ApiDtos.ApiRequestType requestType = ApiDtos.ApiRequestType.PickLineupItems;
            if (Enum.TryParse<ApiDtos.ApiRequestType>(requestPayload.RequestType, out requestType) == false)
            {
                throw new ArgumentException("Unrecognised request type: " + requestPayload.RequestType);
            }

            // Return
            return new ApiDtos.ApiRequestDto
            {
                RequestType = requestType,
                PayloadJson = requestPayload.PayloadJson
            };
        }
    }
}
