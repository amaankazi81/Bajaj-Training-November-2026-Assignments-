**HTTP Status Codes – All 5 Series**



HTTP Status Codes are three-digit numbers returned by a server in response to a client's request. They indicate whether the request was successful, requires further action, or encountered an error.

These status codes are commonly used in web applications, REST APIs, ASP.NET Core Web APIs, and client-server communication.



1xx - Informational - Request received, processing continues

2xx - Success - Request completed successfully

3xx - Redirection - Further action or redirection required

4xx - Client Error - Problem with the client request

5xx - Server Error - Problem while processing the request on the server



1. **1xx – Informational Status Codes :** These status codes indicate that the server has received the request and is continuing to process it.These codes are generally used for communication and processing information rather than indicating that the complete request has finished.



100 : Continue - The server has received the initial part of the request and the client can continue sending the remaining data. Used when the client sends an Expect: 100-continue header.



101 : Switching Protocols - The server agrees to switch the communication protocol requested by the client. Used when upgrading from HTTP to WebSocket, for example.



102 : Processing - Indicates that the server has received the request but has not completed processing it yet. Originally used in WebDAV; it is now deprecated and generally not used.



103 : Early Hints - Allows the server to send preliminary response headers before the final response. Used to help browsers preload important resources such as CSS and JavaScript.



104 : Upload Resumption Supported - A temporary registered extension related to resumable uploads. It indicates support for resuming an interrupted upload; use only when implementing the corresponding protocol extension.



2\. **2xx – Successful Status Codes :** These status codes indicate that the client's request was successfully received, understood, and processed by the server. Use these codes whenever an API request is successfully processed, choosing the specific code according to the result of the operation.



200 : OK - The request was successfully completed. Used for successful GET, PUT, POST, and other requests when an appropriate response is returned.



201 : Created - A new resource has been successfully created. Commonly used after creating a new customer, employee, or order through a POST API.



202 : Accepted - The server has accepted the request but has not completed processing it yet. Used for background jobs, asynchronous tasks, and scheduled operations.



203 : Non-Authoritative Information - The request was successful, but the returned information was modified by an intermediate source. Used when a proxy or intermediary provides altered metadata.



204 : No Content - The request was successful, but there is no response body to return. Commonly used when updating or deleting a record without returning additional data.



205 : Reset Content - The request was successfully processed, and the client is instructed to reset the document or form view. Used when a submitted form should be cleared.



206 : Partial Content - The server returns only a portion of the requested resource. Commonly used when downloading large files in chunks or supporting video streaming.



3\. **3xx – Redirection Status Codes :** These status codes indicate that the requested resource is available at another location or that the client needs to take additional action to complete the request. Use these codes when a resource has moved, a different URL must be accessed, or caching instructions need to be provided.



300 : Multiple Choices - The requested resource has multiple available representations or locations. Used when the client needs to choose between different versions of a resource.



301 : Moved Permanently - The requested resource has permanently moved to a new URL. Used when a website or API endpoint has been permanently shifted to another location.



302 : Found - The requested resource is temporarily available at another URL. Used for temporary redirection, such as redirecting a user to another page.



303 : See Other	- The client should retrieve the requested result from another URL using a GET request. Commonly used after submitting a form to redirect the user to a result page.



304 : Not Modified -Indicates that the requested resource has not changed since the client's last request. Used for browser caching to avoid downloading the same content repeatedly.



305 : Use Proxy	- Indicates that the requested resource must be accessed through a specified proxy. This status code is deprecated and should not be used in modern applications.



306 : Unused -This status code was previously reserved for proxy-related purposes but is no longer used. It should not be returned by modern servers.



4\. **4xx – Client Error Status Codes :** These status codes indicate that there is a problem with the client's request. The issue may be caused by invalid input, missing authentication, insufficient permissions, or requesting a resource that does not exist. Use these codes when the request cannot be completed because of an issue with the request, the user's authentication, permissions, or the requested resource.



400 : Bad Request - The server cannot process the request because it contains invalid or incorrect data. Used when the client sends malformed JSON or invalid request parameters.



401 : Unauthorized - The request requires valid authentication, but the user has not provided valid credentials. Used when a user is not logged in or provides an invalid or expired authentication token.



402 : Payment Required - Reserved for future use and originally intended for payment-related operations. It is rarely used and has no generally established standard usage.



403 : Forbidden	- The server understands the request but refuses to allow access. Used when an authenticated user does not have permission to access a particular resource.



404 : Not Found	- The requested resource or API endpoint does not exist. Used when a user searches for a customer or record that cannot be found.



405 : Method Not Allowed - The HTTP method used is not supported by the requested endpoint. For example, using DELETE on an API endpoint that only supports GET and POST.



406 : Not Acceptable - The server cannot provide a response in a format accepted by the client. Used when the requested response format does not match the available formats.



407 : Proxy Authentication Required - The client must authenticate itself with a proxy server before accessing the requested resource. Used when proxy authentication is required.

408	Request Timeout	The server did not receive the complete request within the allowed time. Used when a client takes too long to send its request.



409 : Conflict - The request conflicts with the current state of the resource. Used when trying to create a duplicate record or update data that conflicts with existing information.



429 : Too Many Requests	- The client has sent too many requests within a specified time period. Used when an API applies rate limiting to prevent excessive requests.



5\. **5xx – Server Error Status Codes :** These status codes indicate that the server encountered an error while processing a valid request. The issue generally occurs because of server-side problems, configuration issues, or unavailable services. Use these codes when the server or an upstream service is unable to process an otherwise valid request.



500 : Internal Server Error - The server encountered an unexpected error and could not complete the request. Used when an application experiences an unhandled exception or unexpected failure.



501 : Not Implemented - The server does not support the functionality required to process the request. Used when the requested HTTP functionality is not implemented by the server.



502 : Bad Gateway - A server acting as a gateway or proxy received an invalid response from an upstream server. Used when an API gateway receives an invalid response from another backend service.



503 : Service Unavailable - The server is temporarily unable to handle requests because of maintenance, overload, or temporary downtime. Used when an application is under maintenance or its services are temporarily unavailable.



504 : Gateway Timeout - A gateway or proxy server did not receive a timely response from an upstream server. Used when a backend service takes too long to respond to an API gateway.



505 : HTTP Version Not Supported - The server does not support the HTTP version used in the request. Used when a client attempts communication using an unsupported HTTP version.



511 : Network Authentication Required -The client must authenticate with the network before accessing the requested resource. Commonly used by captive Wi-Fi portals that require login.





































































