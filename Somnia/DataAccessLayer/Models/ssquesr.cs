using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// quesiti - righe (ss)
/// </summary>
[PrimaryKey("qsr_progr", "qsr_riga", "codditt")]
[Table("ssquesr")]
public partial class ssquesr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo del quesito
    /// </summary>
    [Key]
    public int qsr_progr { get; set; }

    /// <summary>
    /// riga (progr. ) (NB : per ogni quesito c&apos;è sempre almeno una riga)
    /// </summary>
    [Key]
    public int qsr_riga { get; set; }

    /// <summary>
    /// nome operatore (operat) che ha inserito la riga
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? qsr_opnome { get; set; }

    /// <summary>
    /// cod. organig di chi ha inserito la riga
    /// </summary>
    public int qsr_codorga { get; set; }

    /// <summary>
    /// data inserim. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qsr_datins { get; set; }

    /// <summary>
    /// ora ins. (hh,dd) riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qsr_orains { get; set; }

    /// <summary>
    /// tipo attività di riga  : Web o Telefonica o Interna (W, T , I)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qsr_tipor { get; set; } = null!;

    /// <summary>
    /// Descrizione estesa della riga
    /// </summary>
    [Unicode(false)]
    public string qsr_desques { get; set; } = null!;

    /// <summary>
    /// liv di grasdimento della risp. del tecnico 1- 4 ( 1, 2 scarso, 3 e 4 buoino)
    /// </summary>
    public short qsr_voto { get; set; }
}
