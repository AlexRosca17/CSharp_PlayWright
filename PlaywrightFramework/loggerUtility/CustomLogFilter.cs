using log4net.Core;
using log4net.Filter;

namespace PlaywrightFramework.loggerUtility
{
    public class CustomLogFilter : FilterSkeleton
    {
        private readonly string filename;

        public CustomLogFilter(string filename)
        {
            this.filename = filename;
        }

        public override FilterDecision Decide(LoggingEvent loggingEvent)
        {
            var currentMessage = loggingEvent.RenderedMessage;
            return FilterDecision.Accept;
        }
    }
}
