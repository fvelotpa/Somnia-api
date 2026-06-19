using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Articoli root
/// </summary>
[PrimaryKey("arr_codroot", "codditt")]
[Table("artroot")]
[Index("arr_descr", Name = "artroot_i123_2")]
public partial class artroot
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice root
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string arr_codroot { get; set; } = null!;

    /// <summary>
    /// Descrizione root
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string arr_descr { get; set; } = null!;

    /// <summary>
    /// n. liv. di varianti (1-3)
    /// </summary>
    public short arr_numliv { get; set; }

    /// <summary>
    /// lungh. root (1-12)
    /// </summary>
    public short arr_lungroot { get; set; }

    /// <summary>
    /// lungh. 1.a var. (1-8)
    /// </summary>
    public short arr_lungvar1 { get; set; }

    /// <summary>
    /// lungh. 2.a var. (1-8)
    /// </summary>
    public short arr_lungvar2 { get; set; }

    /// <summary>
    /// lungh. 3.a var. (1-8)
    /// </summary>
    public short arr_lungvar3 { get; set; }

    /// <summary>
    /// Prezzi div. per variante  (S/N/1)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string arr_prevar1 { get; set; } = null!;

    [InverseProperty("artroot")]
    public virtual ICollection<artvar> artvars { get; set; } = new List<artvar>();
}
