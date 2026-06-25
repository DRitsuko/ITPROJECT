using System;
using System.IO;
using System.Text;
using ITProjectCostCalculator.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ITProjectCostCalculator.Services
{
    public class DocumentService
    {
        public void SaveCommercialProposal(Project project, string path)
        {
            var html = BuildCommercialProposalHtml(project);
            File.WriteAllText(path, html, Encoding.UTF8);
        }

        public void SaveNmaForm(Project project, string path)
        {
            var html = BuildNmaFormHtml(project);
            File.WriteAllText(path, html, Encoding.UTF8);
        }

        public void SaveCommercialProposalPdf(Project project, string path)
        {
            var doc = CreateCommercialProposalDocument(project);
            doc.GeneratePdf(path);
        }

        public void SaveNmaFormPdf(Project project, string path)
        {
            var doc = CreateNmaDocument(project);
            doc.GeneratePdf(path);
        }

        public void SaveCommercialProposalWord(Project project, string path)
        {
            File.WriteAllText(path, BuildCommercialProposalHtml(project), Encoding.UTF8);
        }

        public void SaveCommercialProposalExcel(Project project, string path)
        {
            File.WriteAllText(path, BuildCommercialProposalExcel(project), Encoding.UTF8);
        }

        public void SaveNmaFormWord(Project project, string path)
        {
            File.WriteAllText(path, BuildNmaFormHtml(project), Encoding.UTF8);
        }

        public void SaveNmaFormExcel(Project project, string path)
        {
            File.WriteAllText(path, BuildNmaFormExcel(project), Encoding.UTF8);
        }

        private IDocument CreateCommercialProposalDocument(Project project)
        {
            return QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text($"Коммерческое предложение: {project.Name}").SemiBold().FontSize(18);

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Описание: {project.Description}").FontSize(12);
                        col.Item().Text($"Заказчик: {project.Customer?.Name ?? "-"}").FontSize(12);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.ConstantColumn(60);
                                columns.ConstantColumn(80);
                                columns.ConstantColumn(80);
                                columns.ConstantColumn(80);
                            });

                            table.Header(headerRow =>
                            {
                                headerRow.Cell().Element(CellStyle).Text("Ресурс");
                                headerRow.Cell().Element(CellStyle).Text("Тип");
                                headerRow.Cell().Element(CellStyle).Text("Услуга");
                                headerRow.Cell().Element(CellStyle).Text("Кол-во");
                                headerRow.Cell().Element(CellStyle).Text("Цена/ед");
                                headerRow.Cell().Element(CellStyle).Text("Себестоимость");
                                headerRow.Cell().Element(CellStyle).Text("Итог");
                            });

                            foreach (var r in project.Resources)
                            {
                                table.Cell().Element(CellStyle).Text(r.ResourceName);
                                table.Cell().Element(CellStyle).Text(r.ResourceType);
                                table.Cell().Element(CellStyle).Text(r.ServiceName);
                                table.Cell().Element(CellStyle).AlignRight().Text(r.Quantity.ToString());
                                table.Cell().Element(CellStyle).AlignRight().Text(r.CostPerUnit.ToString("C"));
                                table.Cell().Element(CellStyle).AlignRight().Text(r.BaseCost.ToString("C"));
                                table.Cell().Element(CellStyle).AlignRight().Text(r.TotalCost.ToString("C"));
                            }

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.Padding(4).Border(1).BorderColor(Colors.Grey.Lighten2).AlignMiddle();
                            }
                        });

                        col.Item().PaddingTop(10).Text($"Себестоимость: {project.BaseCost:C}").FontSize(12);
                        col.Item().Text($"Стоимость с маржой: {project.CostWithMargin:C}").FontSize(12);
                        col.Item().Text($"Чистая прибыль: {project.NetProfit:C}").FontSize(12);
                        col.Item().Text($"Итог с налогом ({project.TaxRate}%): {project.FinalCost:C}").FontSize(12);
                    });

                    page.Footer().AlignCenter().Text("Сгенерировано приложением").FontSize(10);
                });
            });
        }

        private IDocument CreateNmaDocument(Project project)
        {
            return QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text($"Форма стоимости НМА: {project.Name}").SemiBold().FontSize(16);

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Описание: {project.Description}").FontSize(12);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.ConstantColumn(80);
                                columns.ConstantColumn(100);
                                columns.ConstantColumn(100);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Наименование");
                                header.Cell().Element(CellStyle).Text("Кол-во");
                                header.Cell().Element(CellStyle).Text("Цена/ед");
                                header.Cell().Element(CellStyle).Text("Себестоимость");
                            });

                            foreach (var r in project.Resources)
                            {
                                table.Cell().Element(CellStyle).Text(r.ResourceName);
                                table.Cell().Element(CellStyle).AlignRight().Text(r.Quantity.ToString());
                                table.Cell().Element(CellStyle).AlignRight().Text(r.CostPerUnit.ToString("C"));
                                table.Cell().Element(CellStyle).AlignRight().Text(r.BaseCost.ToString("C"));
                            }

                            static IContainer CellStyle(IContainer container) => container.Padding(4).Border(1).BorderColor(Colors.Grey.Lighten2).AlignMiddle();
                        });

                        col.Item().PaddingTop(10).Text($"Итого (без НДС): {project.CostWithMargin:C}").FontSize(12);
                        col.Item().Text($"Налоговая ставка: {project.TaxRate}%").FontSize(12);
                        col.Item().Text($"Итог с налогом: {project.FinalCost:C}").FontSize(12);
                    });

                    page.Footer().AlignCenter().Text("Сгенерировано приложением").FontSize(10);
                });
            });
        }

        private string BuildCommercialProposalHtml(Project project)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!doctype html>");
            sb.AppendLine("<html><head><meta charset=\"utf-8\"><title>Коммерческое предложение</title>");
            sb.AppendLine("<style>body{font-family:Arial,Helvetica,sans-serif;} table{border-collapse:collapse;width:100%;} th,td{border:1px solid #ccc;padding:6px;text-align:left;} th{background:#f0f0f0}</style>");
            sb.AppendLine("</head><body>");
            sb.AppendLine($"<h1>Коммерческое предложение: {System.Net.WebUtility.HtmlEncode(project.Name)}</h1>");
            sb.AppendLine($"<p><strong>Описание:</strong> {System.Net.WebUtility.HtmlEncode(project.Description)}</p>");
            sb.AppendLine($"<p><strong>Заказчик:</strong> {System.Net.WebUtility.HtmlEncode(project.Customer?.Name ?? "-")}</p>");
            sb.AppendLine($"<p><strong>Контакт заказчика:</strong> {System.Net.WebUtility.HtmlEncode(project.Customer?.ContactPerson ?? "-")}</p>");
            sb.AppendLine($"<p><strong>Email заказчика:</strong> {System.Net.WebUtility.HtmlEncode(project.Customer?.Email ?? "-")}</p>");
            sb.AppendLine($"<p><strong>Дата формирования:</strong> {System.DateTime.UtcNow:dd.MM.yyyy}</p>");
            sb.AppendLine($"<p><strong>Техническое задание:</strong> {System.Net.WebUtility.HtmlEncode(project.TechnicalSpecification)}</p>");
            sb.AppendLine("<h2>Ресурсы</h2>");
            sb.AppendLine("<table><thead><tr><th>Ресурс</th><th>Тип</th><th>Услуга</th><th>Кол-во</th><th>Цена/ед</th><th>Себестоимость</th><th>Итог</th></tr></thead><tbody>");
            foreach (var r in project.Resources)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{System.Net.WebUtility.HtmlEncode(r.ResourceName)}</td>");
                sb.AppendLine($"<td>{System.Net.WebUtility.HtmlEncode(r.ResourceType)}</td>");
                sb.AppendLine($"<td>{System.Net.WebUtility.HtmlEncode(r.ServiceName)}</td>");
                sb.AppendLine($"<td>{r.Quantity}</td>");
                sb.AppendLine($"<td>{r.CostPerUnit:C}</td>");
                sb.AppendLine($"<td>{r.BaseCost:C}</td>");
                sb.AppendLine($"<td>{r.TotalCost:C}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</tbody></table>");
            sb.AppendLine("<h3>Итоги</h3>");
            sb.AppendLine($"<p>Себестоимость: <strong>{project.BaseCost:C}</strong></p>");
            sb.AppendLine($"<p>Стоимость с маржой: <strong>{project.CostWithMargin:C}</strong></p>");
            sb.AppendLine($"<p>Чистая прибыль: <strong>{project.NetProfit:C}</strong></p>");
            sb.AppendLine($"<p>Итог с налогом ({project.TaxRate}%): <strong>{project.FinalCost:C}</strong></p>");
            sb.AppendLine("</body></html>");
            return sb.ToString();
        }

        private string BuildCommercialProposalExcel(Project project)
        {
            return BuildCommercialProposalHtml(project);
        }

        private string BuildNmaFormExcel(Project project)
        {
            return BuildNmaFormHtml(project);
        }

        private string BuildNmaFormHtml(Project project)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!doctype html>");
            sb.AppendLine("<html><head><meta charset=\"utf-8\"><title>Форма стоимости НМА</title>");
            sb.AppendLine("<style>body{font-family:Arial,Helvetica,sans-serif;} table{border-collapse:collapse;width:100%;} th,td{border:1px solid #ccc;padding:6px;text-align:left;} th{background:#f0f0f0}</style>");
            sb.AppendLine("</head><body>");
            sb.AppendLine($"<h1>Форма стоимости НМА: {System.Net.WebUtility.HtmlEncode(project.Name)}</h1>");
            sb.AppendLine($"<p><strong>Описание:</strong> {System.Net.WebUtility.HtmlEncode(project.Description)}</p>");
            sb.AppendLine($"<p><strong>Дата исполнения:</strong> {project.StartDate:dd.MM.yyyy} - {project.EndDate:dd.MM.yyyy}</p>");
            sb.AppendLine($"<h2>Статьи расходов (повтор ресурсов)</h2>");
            sb.AppendLine("<table><thead><tr><th>Наименование</th><th>Кол-во</th><th>Цена/ед</th><th>Себестоимость</th></tr></thead><tbody>");
            foreach (var r in project.Resources)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{System.Net.WebUtility.HtmlEncode(r.ResourceName)}</td>");
                sb.AppendLine($"<td>{r.Quantity}</td>");
                sb.AppendLine($"<td>{r.CostPerUnit:C}</td>");
                sb.AppendLine($"<td>{r.BaseCost:C}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</tbody></table>");
            sb.AppendLine("<h3>Итоговая стоимость нематериального актива</h3>");
            sb.AppendLine($"<p>Итого (без НДС): <strong>{project.CostWithMargin:C}</strong></p>");
            sb.AppendLine($"<p>Налоговая ставка: {project.TaxRate}%</p>");
            sb.AppendLine($"<p>Итог с налогом: <strong>{project.FinalCost:C}</strong></p>");
            sb.AppendLine("</body></html>");
            return sb.ToString();
        }
    }
}
