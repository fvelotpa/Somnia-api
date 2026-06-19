using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_anomalie")]
public partial class z_tpa_anomalie
{
    [StringLength(10)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tipo_anomalia { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? cod_anomalia { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descrizione_anomalia { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_ins { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? blocco { get; set; }

    public double? quotazione { get; set; }
}
