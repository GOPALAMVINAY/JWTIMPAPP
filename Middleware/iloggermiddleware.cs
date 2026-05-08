namespace JWTIMPAPP.Middleware
{
    public class iloggermiddleware
    {
        private readonly RequestDelegate _requestDelegate;

        public iloggermiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            //// Log the incoming request
            //Console.WriteLine("Incoming Request: started");
            //// Call the next m
            ///iddleware in the pipeline
            //await _requestDelegate(context);
            //// Log the outgoing response
            //Console.WriteLine("Outgoing Response:ended");
            Console.WriteLine($"Request Started At: {DateTime.Now}");

            await _requestDelegate(context);

            Console.WriteLine($"Response Completed At: {DateTime.Now}");
        }
    }
}
