using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Caselle configuratore
/// </summary>
[PrimaryKey("ca_codconf", "ca_codinsi", "ca_codragg", "ca_codcase", "ca_dtinval", "codditt")]
[Table("caselle")]
public partial class caselle
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string ca_codconf { get; set; } = null!;

    /// <summary>
    /// Cod. insieme
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string ca_codinsi { get; set; } = null!;

    /// <summary>
    /// cod. raggrupp.
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ca_codragg { get; set; } = null!;

    /// <summary>
    /// cod. casella
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string ca_codcase { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime ca_dtinval { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ca_dtfival { get; set; }

    /// <summary>
    /// Descr. casella
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string ca_descase { get; set; } = null!;

    /// <summary>
    /// Descr. ridotta casella (per compos. descriz. art. configurato)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ca_desridot { get; set; } = null!;

    /// <summary>
    /// Id. con S le caselle con prezzo di listino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_quotaz { get; set; } = null!;

    /// <summary>
    /// Id. con S caselle speciali
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_indtesto { get; set; } = null!;

    /// <summary>
    /// Famiglia
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? ca_codcfam { get; set; }

    /// <summary>
    /// Cod. articolo della distinta base associata
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ca_coddb { get; set; }

    [ForeignKey("ca_codconf, ca_codinsi, codditt")]
    [InverseProperty("caselles")]
    public virtual insiemi insiemi { get; set; } = null!;
}
