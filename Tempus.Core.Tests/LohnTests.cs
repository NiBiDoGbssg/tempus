using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tempus.Core;

namespace Tempus.Core.Tests;

[TestClass]
public class LohnTests
{
    [TestMethod(DisplayName = "ABR-03 (TD-08): Stundenlohn mit bezahlter Gutschrift, Zulage und Abzügen")]
    [TestCategory("ABR-03")]
    public void Berechne_StundenlohnMitZulageUndAbzuegen_LiefertErwarteteBetraege()
    {
        const int arbeitsminuten = 450;
        const int gutschriftminuten = 30;
        var eingabe = new LohnEingabe(
            Arbeitgeber: "Testbetrieb",
            Modell: "Stundenlohn",
            Ansatz: 30m,
            Korrektur: 0m,
            Zulagen: 20m,
            Sozialbeitraege: 0m,
            Pensionskasse: 0m,
            Versicherung: 0m,
            Steuer: 0m,
            Weitere: 35m,
            Bemerkung: "",
            Definitiv: false);

        var betrag = Lohn.Berechne(eingabe, arbeitsminuten + gutschriftminuten);

        Assert.AreEqual(480, betrag.Minuten);
        Assert.AreEqual(240m, betrag.Basis);
        Assert.AreEqual(260m, betrag.Brutto);
        Assert.AreEqual(35m, betrag.Abzuege);
        Assert.AreEqual(225m, betrag.Netto);
    }
}
