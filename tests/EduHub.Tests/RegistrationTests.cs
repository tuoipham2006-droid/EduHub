using EduHub.Ch01.Domain;

public class RegistrationTests
{
    [Fact]
    public void Confirm_Pending_ChuyenSangConfirmed()
    {
        var r = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        r.Confirm();
        Assert.Equal(Registration.ConfirmedStatus, r.Status);
    }
}
