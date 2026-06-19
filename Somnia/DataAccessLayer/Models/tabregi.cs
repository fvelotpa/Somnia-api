using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici regione
/// </summary>
[Table("tabregi")]
public partial class tabregi
{
    /// <summary>
    /// Codice Regione
    /// </summary>
    [Key]
    public short tb_codregi { get; set; }

    /// <summary>
    /// Descrizione Regione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desregi { get; set; }

    /// <summary>
    /// Zona Geografica
    /// </summary>
    public short tb_zonag { get; set; }

    /// <summary>
    /// Regione riportata su tabella ministeriale (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_region { get; set; } = null!;

    /// <summary>
    /// Codice regione per addiz.comunale
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_cdregi { get; set; }

    /// <summary>
    /// Rilancio a relativa regione (per elementi come Bolzano ecc.)
    /// </summary>
    public short tb_rlregi { get; set; }

    [InverseProperty("ar_codregiNavigation")]
    public virtual ICollection<aliregi> aliregis { get; set; } = new List<aliregi>();
}
