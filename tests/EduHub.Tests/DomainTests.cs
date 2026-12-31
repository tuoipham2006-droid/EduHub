using EduHub.Ch01.Domain;

public class DomainTests
{
    [Fact]
    public void Confirm_DaHuy_NemLoi()
    {
        // Arrange
        var r = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        r.Cancel();

        // Act
        Action act = () => r.Confirm();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Cancel_Pending_ChuyenSangCancelled()
    {
        // Arrange
        var r = Registration.Create(Guid.NewGuid(), Guid.NewGuid());

        // Act
        r.Cancel();

        // Assert
        Assert.Equal(Registration.CancelledStatus, r.Status);
    }

    [Fact]
    public void AddMember_TrungThanhVien_NemLoi()
    {
        // Arrange
        var club = Club.Create("Tech Club", "AI");
        var member = Member.Create("An", "an@gmail.com", "SV001");
        club.AddMember(member);

        // Act
        Action act = () => club.AddMember(member);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void HasCapacity_DaDay_TraVeFalse()
    {
        // Arrange
        var e = Event.Create(Guid.NewGuid(), "Workshop", DateTime.Now.AddDays(1), 2, true);

        // Act
        var result = e.HasCapacity(2);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CreateMember_EmailSai_NemLoi()
    {
        // Arrange
        var email = "email-khong-hop-le";

        // Act
        Action act = () => Member.Create("An", email, "SV001");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void CreateCheckIn_PhuongThucSai_NemLoi()
    {
        // Arrange
        var method = "Face";

        // Act
        Action act = () => CheckIn.Create(Guid.NewGuid(), method);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }
}
