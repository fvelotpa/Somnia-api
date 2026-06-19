using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class ScaFat_719
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int tm_conto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Ragsociale { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string Tipodoc { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    public int NumDoc { get; set; }

    public short tm_anno { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Datadocumento { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    [Column(TypeName = "money")]
    public decimal? Totale { get; set; }

    [Column(TypeName = "money")]
    public decimal OMAGGI { get; set; }

    [Column(TypeName = "money")]
    public decimal ABBUONO { get; set; }

    [Column(TypeName = "money")]
    public decimal CAPARRA { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string NumSca { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? Data_Scadenza { get; set; }

    [Column(TypeName = "money")]
    public decimal? Val_rata { get; set; }
}
