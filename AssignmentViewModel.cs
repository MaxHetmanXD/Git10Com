using System.Threading.Tasks;

public class AssignmentViewModel : BaseViewModel
{
    public async Task SubmitAssignmentAsync()
    {
        await Database.SaveSubmissionAsync(this.AssignmentId);
        
        this.Status = "Прострочено";
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(UIStatusBadge));
    }
}