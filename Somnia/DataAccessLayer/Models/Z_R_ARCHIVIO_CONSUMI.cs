using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_ARCHIVIO_CONSUMI")]
public partial class Z_R_ARCHIVIO_CONSUMI
{
    public int ID { get; set; }

    public string? nome_societa { get; set; }

    public double? anno { get; set; }

    public string? Codice { get; set; }

    public string? Descrizione { get; set; }

    public string? fornstd { get; set; }

    public double? gen { get; set; }

    public double? feb { get; set; }

    public double? mar { get; set; }

    public double? apr { get; set; }

    public string? mag { get; set; }

    public string? giu { get; set; }

    public string? lug { get; set; }

    public string? ago { get; set; }

    public string? set { get; set; }

    public string? ott { get; set; }

    public string? nov { get; set; }

    public string? dic { get; set; }

    public double? totale_anno { get; set; }
}
