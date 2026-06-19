using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici Attività ATECO
/// </summary>
[Table("tabatec")]
[Index("tb_desatec", Name = "tabatec_keysec")]
public partial class tabatec
{
    /// <summary>
    /// Cod. Attività ATECO
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codatec { get; set; } = null!;

    /// <summary>
    /// Descr. attività ATECO
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desatec { get; set; }

    /// <summary>
    /// Tipologia questionario per SS
    /// </summary>
    public short tb_tipoques { get; set; }

    /// <summary>
    /// Cod. questionario
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codques { get; set; }

    /// <summary>
    /// cod. studio di settore
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_codstse { get; set; }

    /// <summary>
    /// anno attivazione studio di settore
    /// </summary>
    public short tb_annoatss { get; set; }

    /// <summary>
    /// cod. studio di settore (professionisti)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_codstsp { get; set; }

    /// <summary>
    /// anno attivazione studio di settore (professionisti)
    /// </summary>
    public short tb_annoatsp { get; set; }

    /// <summary>
    /// Soppresso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_soppresso { get; set; } = null!;

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtiniz { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtfine { get; set; }
}
