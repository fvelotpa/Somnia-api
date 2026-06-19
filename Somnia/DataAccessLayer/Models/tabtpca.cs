using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codtpca")]
[Table("tabtpca")]
public partial class tabtpca
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo campagna
    /// </summary>
    [Key]
    public short tb_codtpca { get; set; }

    /// <summary>
    /// Descrizione tipo campagna
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_destpca { get; set; } = null!;
}
