ASP.NET Middleware - Middleware are reusable functions used in Pipeline to handle request and response.

Every request in the Pipeline is executed sequentially from top to bottom and reaches Controller endpoint and travels back from bottom to top as response.



Request  ──▶ \[ Exception ] ──▶ \[ Static Files ] ──▶ \[ Routing ] ──▶ \[ Auth ] ──▶ \[ MVC Controller ]

Response ◀── \[  Handler  ] ◀── \[              ] ◀── \[         ] ◀── \[      ] ◀── \[                ]



There are different type of Middlewares in ASP.NET COre as Follows:



1\. **Exception Handling Middleware (USeExceptionHendler)**: It is placed first in the pipeline so that it can catch unhandled exception thrown by Controller or Middleware and redirects to user-friendly error pages.



2\. **HSTS (UseHsts)**: It add HTTP Strict Transport Security header to responses instrcuting browser to only access site over HTTPS.



3\. **HTTPS Redirection (UseHttpsRedirection)**: It Automatically redirect incoming HTTP requests to HTTPS befor processing.



4\. **Static Files (UseStaticFiles)**: It serves static files (css, js, images) directly from wwwroot folder without triggering routing, authentication, etc middleware.



5\. **Routing (UseRouting)**: It matches the incominig requests to the desired endpoints of the Controller's action method and decide which endpoint will execute. eg. https://localhost/{ControllerName}/{ActionMethod}/{Id}



6\. **CORS (UseCors)**: It applies Cross Origin Resource Sharing policy so that it can process request and send response from defined URL.



7\. **Authentication (UseAuthentication)**: It checks cookies, JWT tokens or headers to identify the user identity (Who You Are?).



8\. **Authorization (UseAuthorization)**: It Verifies what the authenticated user is allowed to do.



9\. **Session (UseSession)**: It enable to store session storage to store user-specific cookies for multiple requests.



10\. **Endpoint Execution (MapControllerRoute)**: It is a terminal stage of MVC Pipeline which transfer the request to defined matched controller's action method and render view.

