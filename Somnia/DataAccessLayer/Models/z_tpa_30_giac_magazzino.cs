using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_30_giac_magazzino")]
public partial class z_tpa_30_giac_magazzino
{
    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? codice_articolo { get; set; }

    public int? magaz1 { get; set; }

    public double? qta { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? descrizione_articolo { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? um { get; set; }
}
