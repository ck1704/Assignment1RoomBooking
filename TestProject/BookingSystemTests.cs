using Assignment1RoomBooking;
using xunit
namespace TestProject
{
    public class BookingSystemTests
    {
        [Fact]
        public void ComputerLab_IsSuitable_FailsWhenNotEnoughWorkstations()
        {
            //arrange
            var lab = new ComputerLab(
                "LAB-01",
                "Computing Lab",
                30,
                new List<string> { "Projector" },
                15
                );

            var session = new TeachingSession(
                "Computer Science",
                20,
                new List<string> { "Projector" },
                "2027-04-17",
                "15:00",
                "17:00"
                );

            //act
            bool result = lab.IsSuitable( session );

            Assert.False(result);

        }
    }
}
