using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Distinta base Testata
/// </summary>
[PrimaryKey("db_coddb", "codditt")]
public partial class distba
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Distinta (cod. padre , se articolo particolare)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string db_coddb { get; set; } = null!;

    /// <summary>
    /// Articolo fittizio/fantrasma (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string db_fantasma { get; set; } = null!;

    /// <summary>
    /// Fascia livello per lancio in step successivi (o lowlevelcode)
    /// </summary>
    public short db_fascialiv { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string db_gruppo { get; set; } = null!;

    /// <summary>
    /// Versione Corrente della distinta
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string db_verscorr { get; set; } = null!;

    [InverseProperty("distba")]
    public virtual ICollection<movdi> movdis { get; set; } = new List<movdi>();
}
