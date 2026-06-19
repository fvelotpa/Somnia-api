using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_proposte_mrp")]
public partial class z_tpa_proposte_mrp
{
    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice_articolo { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descrizione { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descrizione2 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? um { get; set; }

    public double? quantita { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_consegna { get; set; }

    public double? forn_pref { get; set; }

    public double? vendibile { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? in_esaurimento { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? critico { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? blocco { get; set; }
}
