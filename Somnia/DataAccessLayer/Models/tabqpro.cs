using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella qualifiche professionali
/// </summary>
[PrimaryKey("tb_codqpro", "codditt")]
[Table("tabqpro")]
public partial class tabqpro
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice  qualifica professionale
    /// </summary>
    [Key]
    public short tb_codqpro { get; set; }

    /// <summary>
    /// Descr. qualifica professionale
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desqpro { get; set; }

    /// <summary>
    /// Tipologia dipendente &apos;I&apos;=interni, &apos;E&apos; = esterni, &apos;T&apos;=esterni tempo e spesa &apos;new 16
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipdip { get; set; } = null!;

    /// <summary>
    /// gest . straordinario ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gesstrao { get; set; } = null!;

    public short tb_fill1n { get; set; }

    /// <summary>
    /// Tipo qualifica professionale
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_tipo { get; set; }

    /// <summary>
    /// Livello qualifica professionale
    /// </summary>
    public short tb_livello { get; set; }
}
