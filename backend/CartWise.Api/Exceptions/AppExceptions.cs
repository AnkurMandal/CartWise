namespace CartWise.Api.Exceptions;

// Services throw these. ErrorHandlingMiddleware turns them into the right HTTP status code.

/// <summary>The requested record does not exist (404).</summary>
public class NotFoundException(string message) : Exception(message);

/// <summary>The request refers to something invalid (400).</summary>
public class BadRequestException(string message) : Exception(message);

/// <summary>The user is not logged in, or the login details are wrong (401).</summary>
public class UnauthorizedException(string message) : Exception(message);

/// <summary>The request clashes with data that already exists (409).</summary>
public class ConflictException(string message) : Exception(message);
