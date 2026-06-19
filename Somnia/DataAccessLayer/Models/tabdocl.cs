using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Associazione Cliente-Tipo documento
/// </summary>
[PrimaryKey("codditt", "tb_coddocl")]
[Table("tabdocl")]
public partial class tabdocl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice associazione Cliente-Tipo documento
    /// </summary>
    [Key]
    public int tb_coddocl { get; set; }

    /// <summary>
    /// Decsrizione associazione Cliente-Tipo documento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desdocl { get; set; }

    /// <summary>
    /// Tipo gestione
    /// </summary>
    public short tb_tipogest { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int tb_conto { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipork { get; set; } = null!;

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_serie { get; set; } = null!;

    /// <summary>
    /// Modello
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modello { get; set; }
}
