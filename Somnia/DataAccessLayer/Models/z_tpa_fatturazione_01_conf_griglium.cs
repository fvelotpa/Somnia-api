using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class z_tpa_fatturazione_01_conf_griglium
{
    [StringLength(40)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? codice { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descrizione { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? cod_cli { get; set; }

    [StringLength(101)]
    [Unicode(false)]
    public string? rag_soc_cli { get; set; }

    public double? qta1 { get; set; }

    public double? importo1 { get; set; }

    public double? qta2 { get; set; }

    public double? importo2 { get; set; }

    public double? port_imp_cli_valore { get; set; }

    public double? port_imp_cli_qta { get; set; }
}
