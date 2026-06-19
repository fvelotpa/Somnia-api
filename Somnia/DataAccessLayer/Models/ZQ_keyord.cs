using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZQ_keyord")]
public partial class ZQ_keyord
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int ko_conto { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string ko_codart { get; set; } = null!;

    public short ko_magaz { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ko_datcons { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ko_tipork { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ko_serie { get; set; } = null!;

    public int ko_numord { get; set; }

    public int ko_riga { get; set; }

    public short ko_anno { get; set; }

    public int ko_commen { get; set; }

    public short ko_impeg { get; set; }

    public short ko_ordin { get; set; }

    public int ko_lotto { get; set; }

    public short ko_fase { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string ko_ubicaz { get; set; } = null!;

    public int ko_commecap { get; set; }

    public int ko_lottop { get; set; }
}
