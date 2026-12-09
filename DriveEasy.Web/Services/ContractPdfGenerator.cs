using DriveEasy.Web.Helpers;
using DriveEasy.Web.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DriveEasy.Web.Services;

public static class ContractPdfGenerator
{
    public static byte[] Generate(Reservation r)
    {
        var car = r.Car!;
        var user = r.User!;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("DriveEasy").FontSize(22).Bold();
                            c.Item().Text("Agence de location de véhicules");
                            c.Item().Text("Avenue Mohammed V, Rabat - 05 37 00 00 00");
                        });
                        row.ConstantItem(180).AlignRight().Column(c =>
                        {
                            c.Item().AlignRight().Text($"Contrat N° DE-{r.Id:D5}").Bold();
                            c.Item().AlignRight().Text($"Établi le {DateTime.Now:dd/MM/yyyy}");
                        });
                    });
                    col.Item().PaddingTop(15).LineHorizontal(1);
                    col.Item().PaddingTop(10).AlignCenter().Text("CONTRAT DE LOCATION DE VÉHICULE").FontSize(15).Bold();
                });

                page.Content().PaddingVertical(15).Column(col =>
                {
                    col.Spacing(15);

                    col.Item().Element(c => Section(c, "Locataire", new[]
                    {
                        ("Nom complet", user.FullName ?? "-"),
                        ("CIN", user.Cin ?? "-"),
                        ("N° de permis", user.DrivingLicenseNumber ?? "-"),
                        ("Téléphone", user.PhoneNumber ?? "-"),
                        ("Email", user.Email ?? "-")
                    }));

                    col.Item().Element(c => Section(c, "Véhicule", new[]
                    {
                        ("Marque / Modèle", $"{car.Brand} {car.Model} ({car.Year})"),
                        ("Immatriculation", car.PlateNumber),
                        ("Catégorie", car.Category.DisplayName()),
                        ("Carburant / Boîte", $"{car.Fuel.DisplayName()} / {car.Transmission.DisplayName()}")
                    }));

                    var rows = new List<(string, string)>
                    {
                        ("Date de départ", r.StartDate.FrDate()),
                        ("Date de retour prévue", r.EndDate.FrDate()),
                        ("Durée", $"{r.Days} jour(s)"),
                        ("Prix journalier", car.PricePerDay.Money()),
                        ("Montant de la location", r.TotalPrice.Money())
                    };
                    if (r.ActualReturnDate.HasValue)
                        rows.Add(("Date de retour réelle", r.ActualReturnDate.Value.FrDate()));
                    if (r.Penalty is > 0)
                        rows.Add(("Pénalité de retard", r.Penalty.Money()));
                    rows.Add(("TOTAL", (r.TotalPrice + (r.Penalty ?? 0)).Money()));

                    col.Item().Element(c => Section(c, "Location", rows.ToArray()));

                    col.Item().Column(c =>
                    {
                        c.Item().Text("Conditions générales").Bold().FontSize(12);
                        c.Item().PaddingTop(5).Text(
                            "1. Le véhicule est remis avec le plein et doit être restitué dans le même état.\n" +
                            "2. Tout jour de retard est facturé 1,5 fois le prix journalier.\n" +
                            "3. Le locataire est responsable des infractions commises pendant la location.\n" +
                            "4. Le locataire doit présenter sa CIN et son permis de conduire en cours de validité.")
                            .FontSize(10);
                    });

                    col.Item().PaddingTop(30).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Signature du locataire").Bold();
                            c.Item().PaddingTop(40).LineHorizontal(0.5f);
                        });
                        row.ConstantItem(60);
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Signature et cachet de l'agence").Bold();
                            c.Item().PaddingTop(40).LineHorizontal(0.5f);
                        });
                    });
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("DriveEasy - Contrat généré automatiquement - Page ");
                    t.CurrentPageNumber();
                });
            });
        }).GeneratePdf();
    }

    private static void Section(IContainer container, string title, (string Label, string Value)[] rows)
    {
        container.Column(col =>
        {
            col.Item().Text(title).Bold().FontSize(12);
            col.Item().PaddingTop(5).Table(table =>
            {
                table.ColumnsDefinition(cd =>
                {
                    cd.ConstantColumn(170);
                    cd.RelativeColumn();
                });
                foreach (var (label, value) in rows)
                {
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(label).SemiBold();
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(value);
                }
            });
        });
    }
}
