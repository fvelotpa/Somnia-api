using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "rl_codart", "rl_matric", "codditt")]
[Table("TTNNMATR")]
public partial class TTNNMATR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod articolo del prodotto
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string rl_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string rl_matric { get; set; } = null!;

    /// <summary>
    /// Moduli acquistati (bundle)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string rl_moduliacq { get; set; } = null!;

    /// <summary>
    /// Moduli installati
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string rl_moduliinst { get; set; } = null!;

    /// <summary>
    /// release (es 7 oppure 8)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string rl_rel { get; set; } = null!;

    /// <summary>
    /// numero utenti
    /// </summary>
    public short rl_numut { get; set; }

    /// <summary>
    /// data scadenza della chiave
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datscadk { get; set; }

    /// <summary>
    /// data rilascio della chiave definitiva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datrilkd { get; set; }

    /// <summary>
    /// demo s/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_demo { get; set; } = null!;

    /// <summary>
    /// chiave definitiva S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_chiavedef { get; set; } = null!;

    /// <summary>
    /// chiave rivenditore S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_chiaveriv { get; set; } = null!;

    /// <summary>
    /// cod. settore
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? rl_codsett { get; set; }

    /// <summary>
    /// data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtultagg { get; set; }

    /// <summary>
    /// descrizione attività utente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rl_desattivit { get; set; }

    /// <summary>
    /// valore licenza UF (rel 13)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rl_vallic { get; set; }

    /// <summary>
    /// valore canone UF (rel 13)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rl_valcan { get; set; }
}
