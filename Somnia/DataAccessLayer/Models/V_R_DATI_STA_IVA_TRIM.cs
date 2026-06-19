using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_DATI_STA_IVA_TRIM
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int tm_conto { get; set; }

    public short tm_anno { get; set; }

    [StringLength(31)]
    [Unicode(false)]
    public string? DOC { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_despaga { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? an_stato { get; set; }

    public short? tb_codpaga { get; set; }

    public short? an_zona { get; set; }
}
