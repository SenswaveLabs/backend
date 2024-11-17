namespace Senswave.Homes.Domain.ShareHomes.Enums;

public enum HomeSharingType
{
    Invalid = -2,
    Empty = -1,
    /* User can use endpoints:
        - GET HOME
        - GET HOMES
        - GET ROOMS */
    Get = 0,

    /* User can use endpoints:
        - PATCH HOME
        - PUT HOME LOCATION
        - POST ROOMS
        - PATCH ROOMS
        - ALL ENDPOINT FROM GET PRIVILEGE*/
    Manage = 1
}