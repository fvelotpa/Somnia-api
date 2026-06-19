using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "icc_codstabini", "icc_tiporkini", "icc_serieini", "icc_tpbfini", "icc_contoini", "icc_codaz", "icc_esterno", "icc_linkedserver", "icc_coddittfin")]
[Table("icomrepdoc")]
public partial class icomrepdoc
{
    [StringLength(1)]
    [Unicode(false)]
    public string icc_tipo { get; set; } = null!;

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int icc_codstabini { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string icc_tiporkini { get; set; } = null!;

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string icc_serieini { get; set; } = null!;

    [Key]
    public short icc_tpbfini { get; set; }

    [Key]
    public int icc_contoini { get; set; }

    [Key]
    [StringLength(25)]
    [Unicode(false)]
    public string icc_codaz { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string icc_esterno { get; set; } = null!;

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string icc_linkedserver { get; set; } = null!;

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string icc_coddittfin { get; set; } = null!;

    public int icc_codstabfin { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string icc_tiporkfin { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string icc_seriefin { get; set; } = null!;

    public short icc_tpbffin { get; set; }

    public short icc_codmagafin { get; set; }

    public short icc_codcaumfin { get; set; }

    public int icc_contofin { get; set; }
}
