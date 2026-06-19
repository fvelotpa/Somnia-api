using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_P_Matricole")]
public partial class ZRD_P_Matricole
{
    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }

    public int? ID { get; set; }

    public int? IDStmEti { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CodArt { get; set; }

    public int? contatore { get; set; }

    public int? IdTpMat { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? matricola { get; set; }

    public int? Anno { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? tprk { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? se { get; set; }

    public int? NumDoc { get; set; }

    public int? Riga { get; set; }
}
