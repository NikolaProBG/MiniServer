namespace MiniServer.HTTP.Enums
{
    // Статус кодовете на отговора. Всяко име има числова стойност,
    // така (int)HttpResponseStatusCode.NotFound дава 404.
    public enum HttpResponseStatusCode
    {
        Ok = 200,
        Created = 201,
        Found = 302,
        SeeOther = 303,
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404,
        InternalServerError = 500
    }
}
