using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_Mag32
{
    [StringLength(18)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string Descrizione { get; set; } = null!;

    [StringLength(8)]
    [Unicode(false)]
    public string? codCER { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? descCER { get; set; }

    public short Maga { get; set; }

    public double Esistenza { get; set; }
}
