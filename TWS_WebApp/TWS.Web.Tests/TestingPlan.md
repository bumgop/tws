# TWS Web Application Testing Plan

## Test Categories

### 1. Unit Tests
- **Models**: Validation rules, business logic
- **Services**: HTML sanitization, file storage, audit logging
- **Controllers**: Input validation, authorization, error handling, FTS5 query sanitization
- **Background Services**: Broadcast scheduling, audit retention
- **ViewModels**: Enhanced validation attributes, input constraints

### 2. Integration Tests
- **Authentication**: Login/logout flows, role-based access
- **API Endpoints**: File upload, AJAX operations
- **Database Operations**: CRUD operations, data integrity

### 3. Security Tests
- **XSS Protection**: HTML sanitization effectiveness in all user inputs
- **SQL Injection Prevention**: FTS5 query sanitization, parameterized queries
- **File Upload Security**: Magic byte validation, size limits
- **Authentication**: Password policies, account lockout
- **Authorization**: Admin-only access enforcement
- **Input Validation**: Length limits, format validation, special character handling

### 4. Performance Tests
- **Database Queries**: Pagination efficiency
- **File Operations**: Upload/download performance
- **Background Services**: Resource usage monitoring

## Test Coverage Areas

### Critical Components
1. **Story Management**: CRUD operations, validation, HTML sanitization
2. **Search Functionality**: FTS5 query sanitization, special character handling
3. **File Upload System**: Security, validation, storage
4. **Authentication System**: Login, password policies, lockout
5. **User Management**: Input sanitization, validation rules
6. **Audit Logging**: Data capture, retention policies
7. **Broadcast Scheduling**: Timing accuracy, publication logic
8. **HTML Sanitization**: XSS prevention, content preservation
9. **View Models**: Enhanced validation, input constraints
10. **ArchiveControllerTests**: FTS5 query sanitization
11. **StoriesControllerTests**: HTML sanitization in CRUD operations
12. **UsersControllerTests**: Input sanitization in user management
13. **StoryViewModelTests**: Enhanced validation attributes
14. **UserViewModelTests**: Username patterns, password requirements
15. **HtmlSanitizerServiceTests**: Additional sanitization scenarios

### Test Data Requirements
- Valid/invalid story data with HTML content
- Malicious file uploads
- XSS attack vectors in all text inputs
- FTS5 special characters and edge cases
- Authentication scenarios
- Scheduled broadcast timing
- User input with special characters
- Invalid URL formats
- Boundary value testing for string lengths

## Running Tests

```bash
# Run all tests
dotnet test

# Run specific test category
dotnet test --filter Category=Unit
dotnet test --filter Category=Integration
dotnet test --filter Category=Security

# Generate coverage report
dotnet test --collect:"XPlat Code Coverage"
```

## Test Environment Setup
- In-memory database for unit tests (no FTS5 support)
- Test web application factory for integration tests
- Mock services for isolated testing
- Test data seeding for consistent scenarios
- HTML sanitizer service mocking for security tests
- Validation context setup for view model tests