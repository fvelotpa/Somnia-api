using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Post (accessi per liste ) (SU)
/// </summary>
[PrimaryKey("spa_postid", "spa_codsuli")]
[Table("supostal")]
[Index("spa_postid", Name = "supostal_sur_relid")]
public partial class supostal
{
    /// <summary>
    /// id post  (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int spa_postid { get; set; }

    /// <summary>
    /// cod. lista relazioni
    /// </summary>
    [Key]
    public int spa_codsuli { get; set; }

    /// <summary>
    /// Può fare commenti Si, No, D=Non Derogare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spa_cancomm { get; set; } = null!;

    /// <summary>
    /// Può dire mi piace Si, No, D=Non Derogare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spa_canilike { get; set; } = null!;

    /// <summary>
    /// Può modificare il/i  file e/o oggetto gestionale Si, No, D=Non Derogare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spa_canmodi { get; set; } = null!;
}
