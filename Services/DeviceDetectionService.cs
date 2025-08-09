using DeviceDetectorNET;
using DeviceDetectorNET.Parser;

namespace io.bjugard.HNUnfurl.Services;

public class DeviceDetectionService(IHttpContextAccessor httpContextAccessor)
{
    public bool IsBot() => DetectDevice()?.IsBot() == true;

    private DeviceDetector DetectDevice()
    {
        var request = httpContextAccessor.HttpContext?.Request;
        
        if (request == null) return null;
        
        DeviceDetector.SetVersionTruncation(VersionTruncation.VERSION_TRUNCATION_NONE);

        var userAgent = request.Headers.UserAgent;
        var headers = request.Headers.ToDictionary(a => a.Key, a => a.Value.ToArray().FirstOrDefault());
        var clientHints = ClientHints.Factory(headers);

        var dd = new DeviceDetector(userAgent, clientHints);
        
        dd.Parse();
        
        return dd;
    }
}