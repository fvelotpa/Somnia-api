using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_listini_01")]
public partial class z_tpa_listini_01
{
    [StringLength(30)]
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
    public string? descrizione { get; set; }

    public int? cod_lavo { get; set; }

    public double? conto { get; set; }

    public double? cod_listino { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? um1 { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? um2 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? gruppo { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? famprod { get; set; }

    public int? cod_valuta { get; set; }

    public double? prezzo { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? data_inizio { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? data_fine { get; set; }

    public double? da_quant { get; set; }

    public double? a_quant { get; set; }

    public double? per_qta { get; set; }
}
