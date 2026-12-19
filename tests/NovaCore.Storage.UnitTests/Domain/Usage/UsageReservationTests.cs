namespace NovaCore.Storage.UnitTests.Domain.Usage;

public class UsageReservationTests
{
    private static readonly DateTime _now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static UsageReservation Reserve() => UsageReservation.Create(
        Guid.NewGuid(),
        null,
        Guid.NewGuid(),
        1000,
        2,
        _now.AddMinutes(15));

    [Fact]
    public void Commit_ClosesReservation()
    {
        var reservation = Reserve();

        reservation.Commit(_now);

        reservation.Status.ShouldBe(ReservationStatus.Committed);
    }

    [Fact]
    public void Commit_RejectsExpired()
    {
        var reservation = Reserve();

        Should.Throw<Exception>(() => reservation.Commit(_now.AddHours(1)));
    }

    [Fact]
    public void Release_CanHappenOnlyOnce()
    {
        var reservation = Reserve();
        reservation.Release();

        Should.Throw<Exception>(() => reservation.Release());
    }

    [Fact]
    public void Expire_RequiresDeadlinePassed()
    {
        var reservation = Reserve();

        Should.Throw<Exception>(() => reservation.Expire(_now));

        reservation.Expire(_now.AddHours(1));
        reservation.Status.ShouldBe(ReservationStatus.Expired);
    }

    [Fact]
    public void Create_RejectsZeroBytes()
    {
        Should.Throw<Exception>(() => UsageReservation.Create(
            Guid.NewGuid(),
            null,
            Guid.NewGuid(),
            0,
            1,
            _now));
    }
}
