using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testate Cicli
/// </summary>
[PrimaryKey("codditt", "tb_codcicl")]
[Table("tabcicl")]
public partial class tabcicl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Ciclo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tb_codcicl { get; set; } = null!;

    /// <summary>
    /// Descrizione Ciclo
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string tb_descicl { get; set; } = null!;

    /// <summary>
    /// Versione Corrente
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tb_verscorr { get; set; } = null!;
}
