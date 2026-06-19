using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "stm_anno", "stm_prog", "stm_codstu", "stm_tipred")]
[Table("stumodm")]
public partial class stumodm
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int stm_anno { get; set; }

    /// <summary>
    /// Progressivo dello studio
    /// </summary>
    [Key]
    public int stm_prog { get; set; }

    /// <summary>
    /// Codice studio
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string stm_codstu { get; set; } = null!;

    /// <summary>
    /// Ricavi
    /// </summary>
    public int? stm_ricavi { get; set; }

    /// <summary>
    /// Annotazione distinta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? stm_anndis { get; set; }

    /// <summary>
    /// Esclusione per punto/attività
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? stm_esclu { get; set; }

    /// <summary>
    /// Prefisso che indica il record (M0xx)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? stm_pref { get; set; }

    /// <summary>
    /// Identifica la tipologia di reddito (0 redditi, 1 contabilità)
    /// </summary>
    [Key]
    public int stm_tipred { get; set; }
}
