using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Note clienti/fornitori per documenti
/// </summary>
[PrimaryKey("tb_codnote", "codditt")]
[Table("tabnotecf")]
public partial class tabnotecf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo della nota
    /// </summary>
    [Key]
    public int tb_codnote { get; set; }

    /// <summary>
    /// Descr. breve uso della nota
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string tb_desnote { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime tb_datagg { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tb_datscad { get; set; }

    public int tb_prior { get; set; }

    [Unicode(false)]
    public string? tb_testonot { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_insoff { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_insord { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_insimp { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_insdocem { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_insdocric { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_insdocriep { get; set; } = null!;
}
