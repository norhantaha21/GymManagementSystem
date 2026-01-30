namespace GymManagmentDAL.Entities;

public class Member : GymUser
{
    //Join date is CreateAt

    public string Photo { get; set; } = null!;
    public HealthRecord HealthRecord { get; set; } = new HealthRecord();
    public Address Address { get; set; } = new Address();

    public ICollection<MemberSession> MemberSessions { get; set; } = new List<MemberSession>();
    public ICollection<MemberShip> MemberPlan { get; set; } = new List<MemberShip>();
}
