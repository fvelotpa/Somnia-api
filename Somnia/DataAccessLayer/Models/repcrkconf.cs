using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella config. serie per punto cassa/tipork
/// </summary>
[PrimaryKey("codditt", "rc_codrepc", "rc_tipork")]
[Table("repcrkconf")]
public partial class repcrkconf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Punto Cassa
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string rc_codrepc { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string rc_tipork { get; set; } = null!;

    /// <summary>
    /// Serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rc_serie { get; set; } = null!;
}
