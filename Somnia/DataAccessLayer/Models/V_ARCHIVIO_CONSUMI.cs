using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_ARCHIVIO_CONSUMI
{
    public string? codditt { get; set; }

    public double? mm_anno { get; set; }

    public string? mm_codart { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? ar_descr { get; set; }

    public double? Gen { get; set; }

    public double? Feb { get; set; }

    public double? Mar { get; set; }

    public double? Apr { get; set; }

    public double? Mag { get; set; }

    public double? Giu { get; set; }

    public double? Lug { get; set; }

    public double? Ago { get; set; }

    public double? Set { get; set; }

    public double? Ott { get; set; }

    public double? Nov { get; set; }

    public double? Dic { get; set; }
}
