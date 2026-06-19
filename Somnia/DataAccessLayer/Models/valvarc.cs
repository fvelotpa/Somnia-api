using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori varianti di config.
/// </summary>
[PrimaryKey("tca_codvarc", "tca_codragg", "tca_codcase", "codditt")]
[Table("valvarc")]
public partial class valvarc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. varainte di config.
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tca_codvarc { get; set; } = null!;

    /// <summary>
    /// Cod. raggruppamento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tca_codragg { get; set; } = null!;

    /// <summary>
    /// Cod casella
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tca_codcase { get; set; } = null!;

    /// <summary>
    /// Descr. casella
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tca_descase { get; set; } = null!;

    /// <summary>
    /// descr ridotta della casella
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tca_desridot { get; set; } = null!;

    /// <summary>
    /// Id. con S le caselle con prezzo di listino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tca_quotaz { get; set; } = null!;

    /// <summary>
    /// Id. con S caselle speciali
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tca_indtesto { get; set; } = null!;

    /// <summary>
    /// Obbligo indicaz. misura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tca_indmis { get; set; } = null!;
}
