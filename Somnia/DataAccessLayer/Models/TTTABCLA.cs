using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codpcon", "tb_codclas")]
[Table("TTTABCLAS")]
public partial class TTTABCLA
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    /// <summary>
    /// Codice Classe
    /// </summary>
    [Key]
    public short tb_codclas { get; set; }

    /// <summary>
    /// Descrizione Classe
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desclas { get; set; }

    /// <summary>
    /// Codice Gruppo di Contabilita&apos;
    /// </summary>
    public short tb_gruclas { get; set; }

    /// <summary>
    /// descr gruppo (unbound)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desgrucl { get; set; }
}
