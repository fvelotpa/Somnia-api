using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_ARCHIVIO_CONSUMI")]
public partial class ZRD_ARCHIVIO_CONSUMI
{
    public int ID { get; set; }

    public string? nome_societa { get; set; }

    public int? anno { get; set; }

    public string? Codice { get; set; }

    public string? Descrizione { get; set; }

    public string? fornstd { get; set; }

    public double? gen { get; set; }

    public double? feb { get; set; }

    public double? mar { get; set; }

    public double? apr { get; set; }

    public double? mag { get; set; }

    public double? giu { get; set; }

    public double? lug { get; set; }

    public double? ago { get; set; }

    public double? set { get; set; }

    public double? ott { get; set; }

    public double? nov { get; set; }

    public double? dic { get; set; }

    public double? totale_anno { get; set; }
}
