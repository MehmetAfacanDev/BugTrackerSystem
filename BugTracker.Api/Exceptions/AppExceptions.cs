namespace BugTracker.Api.Exceptions;

// Servis katmanı HTTP bilmez; anlamlı bir hata fırlatır, GlobalExceptionMiddleware koda çevirir
public class BusinessRuleException(string message) : Exception(message); // 400
public class UnauthorizedException(string message) : Exception(message); // 401
public class ForbiddenException(string message) : Exception(message);    // 403
public class NotFoundException(string message) : Exception(message);     // 404
