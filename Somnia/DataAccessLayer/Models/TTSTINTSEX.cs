using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_tipoop", "tt_codfis", "tt_codfis2")]
[Table("TTSTINTSEX")]
public partial class TTSTINTSEX
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short tt_tipoop { get; set; }

    public int tt_conto { get; set; }

    [Key]
    [StringLength(16)]
    [Unicode(false)]
    public string tt_codfis { get; set; } = null!;

    public int tt_conto2 { get; set; }

    [Key]
    [StringLength(16)]
    [Unicode(false)]
    public string tt_codfis2 { get; set; } = null!;

    /// <summary>
    /// non gestito per ora
    /// </summary>
    public int tt_rigaprog { get; set; }
}
