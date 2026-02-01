namespace LocomotiveManagement.Web.Models;

// ViewModel for the Error view
public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}