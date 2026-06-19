using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_DBCENT_DESC
{
    [StringLength(40)]
    [Unicode(false)]
    public string AAar_descr { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string BBar_codart { get; set; } = null!;

    [StringLength(80)]
    [Unicode(false)]
    public string CCdescIng { get; set; } = null!;
}
