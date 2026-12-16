using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tempus.Core;

namespace Tempus.Core.Tests;

[TestClass]
public class ArbeitszeitTests
{
    [TestMethod(DisplayName = "ABR-01 (TD-05): Arbeit am planfreien Tag ergibt +120 Minuten Tagesdifferenz")]
    [TestCategory("ABR-01")]
    public void Berechne_ArbeitAmPlanfreienTag_ErgibtPositiveTagesdifferenz()
    {
        var arbeitsminuten = Arbeitszeit.Netto(von: 8 * 60, bis: 10 * 60, pause: 0);

        var tageswert = Arbeitszeit.Berechne(plan: 0, arbeit: arbeitsminuten, bewilligteAbsenz: null);

        Assert.AreEqual(0, tageswert.Soll);
        Assert.AreEqual(120, tageswert.Arbeit);
        Assert.AreEqual(0, tageswert.Gutschrift);
        Assert.AreEqual(120, tageswert.Differenz);
    }

    [TestMethod]
    [TestCategory("ABR-02")]
    [DataRow("Ferien", 480, 0, DisplayName = "ABR-02 (TD-06): Bewilligte Ferien werden gutgeschrieben")]
    [DataRow("Gleitzeitabbau", 0, -480, DisplayName = "ABR-02 (TD-07): Bewilligter Gleitzeitabbau belastet das Zeitkonto")]
    public void Berechne_BewilligteAbsenz_ErgibtErwarteteGutschriftUndDifferenz(
        string absenz, int erwarteteGutschrift, int erwarteteDifferenz)
    {
        var tageswert = Arbeitszeit.Berechne(plan: 480, arbeit: 0, bewilligteAbsenz: absenz);

        Assert.AreEqual(480, tageswert.Soll);
        Assert.AreEqual(0, tageswert.Arbeit);
        Assert.AreEqual(erwarteteGutschrift, tageswert.Gutschrift);
        Assert.AreEqual(erwarteteDifferenz, tageswert.Differenz);
    }
}
