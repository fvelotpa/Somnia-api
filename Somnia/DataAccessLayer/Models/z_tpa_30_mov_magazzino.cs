using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_30_mov_magazzino")]
public partial class z_tpa_30_mov_magazzino
{
    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? numero_completo_doc { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? tipo_doc { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? descrizione_doc { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? serie_doc { get; set; }

    public int? anno_doc { get; set; }

    public int? numero_doc { get; set; }

    public int? numero_riga { get; set; }

    public int? causale1 { get; set; }

    public int? causale2 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? codice_articolo { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? um { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descrizione_articolo { get; set; }

    public double? qta { get; set; }

    public int? magaz1 { get; set; }

    public int? magaz2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_doc { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descrizione_causale { get; set; }

    public double? carichi { get; set; }

    public double? scarichi { get; set; }

    public double? progressivo_giacenza { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_ultagg { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? doppia_causale { get; set; }

    public double? progressivo { get; set; }

    public int? segno { get; set; }
}
