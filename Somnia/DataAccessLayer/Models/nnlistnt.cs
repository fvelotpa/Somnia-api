using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("nnl_pref", "nnl_mod", "nnl_numut", "codditt", "nnl_anno")]
public partial class nnlistnt
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Prefisso cod. art. a listyino (es. BX, BE)
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string nnl_pref { get; set; } = null!;

    /// <summary>
    /// n. ident. del modulo (o del bundle) come da listino
    /// </summary>
    [Key]
    public short nnl_mod { get; set; }

    /// <summary>
    /// n. utenti (0= utente aggiuntivo)
    /// </summary>
    [Key]
    public short nnl_numut { get; set; }

    /// <summary>
    /// prezzo licenza
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnl_przlic { get; set; }

    /// <summary>
    /// prezzo canone annuale
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnl_przcan { get; set; }

    /// <summary>
    /// n. ident. del modulo (o del bundle) come da busrila
    /// </summary>
    public short nnl_modrila { get; set; }

    /// <summary>
    /// anno del listono (0=corrente)
    /// </summary>
    [Key]
    public short nnl_anno { get; set; }
}
