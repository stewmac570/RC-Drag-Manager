using System;
using System.Collections.Generic;
using System.Linq;
using RCDragManagerProd.Controllers;
using RCDragManagerProd.Domain;
using RCDragManagerProd.Tests.Helpers;

namespace RCDragManagerProd.Tests;

/// <summary>
/// Guards the no-buyback path for Multi-Car Round Robin: every car entry must
/// seed the director-controlled Pro Ladder finals after the configured RR rounds.
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class MultiCarNoBuybackFinalsTests
{
    [TestMethod]
    public void NoBuyback_RoundRobinComplete_GatesAndStartsFullFieldFinals()
    {
        var session = new RaceSession
        {
            EventName = "Multi-Car no-buyback finals",
            EventDate = new DateTime(2026, 9, 9),
            RaceType = RaceTypes.MultiCarRoundRobin,
            ClassType = "Heads Up",
            RoundRobinVariant = "QMDRA",
            RoundsToRun = 1,
            DriverEntries = new List<RaceSessionDriverEntry>
            {
                Entry(1, 10, "Alex", "A1"),
                Entry(2, 10, "Alex", "A2"),
                Entry(3, 20, "Blair", "B1"),
                Entry(4, 30, "Casey", "C1")
            }
        };
        var drivers = session.DriverEntries
            .Select(e => new Driver { Id = e.RaceEntryId, Name = e.DriverName + " — " + e.CarName })
            .ToList();
        var controller = new RaceController(session, new NoOpStandingsDialogService());

        controller.GenerateBracket(RaceTypes.MultiCarRoundRobin, drivers);
        foreach (var match in controller.PeekUpcomingMatches(20).ToList())
            controller.SubmitWinner(match.MatchId, firstOption: true);

        Assert.IsTrue(controller.IsFinalsPending);
        Assert.AreEqual(RaceController.FinalsReasonRoundRobinAllAdvance, controller.FinalsPendingReason);
        Assert.AreEqual(RaceTypes.MultiCarRoundRobin, session.RaceType,
            "Finals must wait for the race director to start them.");

        controller.StartFinals();

        Assert.AreEqual(RaceTypes.Finals, session.RaceType);
        Assert.IsFalse(controller.IsFinalsPending);
        var finalists = controller.BuildCurrentBracketRows()
            .Where(row => !row.IsHeader)
            .SelectMany(row => new[] { row.Driver1, row.Driver2 })
            .Where(name => !string.IsNullOrWhiteSpace(name) &&
                           !string.Equals(name, "BYE", StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        CollectionAssert.AreEquivalent(drivers.Select(driver => driver.Name).ToList(), finalists,
            "All four car entries must seed the Pro Ladder finals.");
    }

    private static RaceSessionDriverEntry Entry(int raceEntryId, int driverId, string driverName, string carName) => new()
    {
        RaceEntryId = raceEntryId,
        DriverID = driverId,
        DriverName = driverName,
        CarID = raceEntryId,
        CarName = carName
    };
}
