using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codcove", "codditt")]
[Table("TTTABCOVE")]
public partial class TTTABCOVE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice Contropartita
    /// </summary>
    [Key]
    public short tb_codcove { get; set; }

    /// <summary>
    /// Conto di contropartita CG
    /// </summary>
    public int tb_concove { get; set; }

    /// <summary>
    /// Descrizione Contropartita (utente)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descove { get; set; }

    /// <summary>
    /// Conto di CA associata
    /// </summary>
    public int tb_concova { get; set; }

    /// <summary>
    /// dec conto di ca
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descova { get; set; }

    /// <summary>
    /// desc conto di cg (unbound)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descovecg { get; set; }

    /// <summary>
    /// desc conto di ca (unbound)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descoveca { get; set; }
}
