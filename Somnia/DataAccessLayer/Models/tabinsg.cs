using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Inizializzazioni azienda-database
/// </summary>
[Table("tabinsg")]
public partial class tabinsg
{
    /// <summary>
    /// Cod (sempre 1)
    /// </summary>
    [Key]
    public short tb_codinsg { get; set; }

    /// <summary>
    /// Valuta azienda-database  L=Lire E=euro C=chf U=usd Y=yen S=lira sterlina A=altro, blank=indefinita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_opz_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 16
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 17
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 18
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 19
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 20
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 21
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 22
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 23
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 24
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 25
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 26
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 27
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 28
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 29
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 30
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod2_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 31
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 32
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 33
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 34
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 35
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 36
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 37
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 38
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 39
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 40
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 41
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 42
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 43
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 44
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 45
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod3_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 46
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 47
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 48
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 49
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 50
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 51
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 52
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 53
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 54
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 55
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 56
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 57
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 58
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 59
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 60
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mod4_15 { get; set; } = null!;

    /// <summary>
    /// cod. indir. sede luogo es. attività estero  (persona fisica)  (cod.indirizzo = 4)
    /// </summary>
    public int tb_destcorr { get; set; }

    /// <summary>
    /// cod. indir. sede legale o res. italiana o dom fisc in italia     (cod.indirizzo = 2)
    /// </summary>
    public int tb_destsedel { get; set; }

    /// <summary>
    /// cod. indir. sede domicilio fiscale per provv. amm.  (cod.indirizzo = 1)
    /// </summary>
    public int tb_destdomf { get; set; }

    /// <summary>
    /// cod. indir. sede residenza o sede legale estera   (cod.indirizzo = 3)
    /// </summary>
    public int tb_destresan { get; set; }

    /// <summary>
    /// anno corrente dichiarazioni redditi
    /// </summary>
    public short tb_annodich { get; set; }

    /// <summary>
    /// anno corrente dichiarazioni sost. d&apos;imposta
    /// </summary>
    public short tb_anno770 { get; set; }

    /// <summary>
    /// anno corrente gestione paghe
    /// </summary>
    public short tb_annopaghe { get; set; }

    /// <summary>
    /// serie di 12 flag utilizzabili relatve al db : 1.o byte se S crea autom. covg/covp creando/modificando/annull anagpc
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? tb_codditcsc { get; set; }

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_16 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_17 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_18 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_19 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_20 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_21 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_22 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_23 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_24 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_25 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_26 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_27 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_28 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_29 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup_30 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_16 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_17 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_18 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_19 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_20 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_21 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_22 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_23 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_24 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_25 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_26 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_27 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_28 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_29 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsupext_30 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_16 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_17 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_18 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_19 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_20 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_21 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_22 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_23 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_24 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_25 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_26 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_27 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_28 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_29 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptn_30 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_16 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_17 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_18 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_19 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_20 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_21 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_22 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_23 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_24 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_25 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_26 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_27 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_28 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_29 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modptnext_30 { get; set; } = null!;

    public short tb_seriemaxlen { get; set; }

    public short tb_maxlencodart { get; set; }

    /// <summary>
    /// Indica se le password salvate sulle anagrafiche clienti\fornitori, leads, ecc... devono essere codificate oppure no sul database.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codificapwdanag { get; set; } = null!;

    /// <summary>
    /// Gestione Sconti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestsconti { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattasc1 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattasc2 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattasc3 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattasc4 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattasc5 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattasc6 { get; set; } = null!;

    /// <summary>
    /// Gestisci sconto A - specifico cliente / articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattasca { get; set; } = null!;

    /// <summary>
    /// Gestisci sconto B - articolo / classe cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattascb { get; set; } = null!;

    /// <summary>
    /// Gestisci sconto C - cliente / classe articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattascc { get; set; } = null!;

    /// <summary>
    /// Gestisci sconto D - classe articolo / classe cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattascd { get; set; } = null!;

    /// <summary>
    /// Gestisci sconto E - generico articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattasce { get; set; } = null!;

    /// <summary>
    /// Gestisci sconto F - generico cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattascf { get; set; } = null!;

    /// <summary>
    /// Priorità Sconti
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string tb_priorsconti { get; set; } = null!;

    /// <summary>
    /// Ignora altri sconti se trovato sconto specifico cliente / articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sconspecnocum { get; set; } = null!;

    /// <summary>
    /// Classe sconto cliente presa da numero listino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sconclclidalist { get; set; } = null!;

    /// <summary>
    /// Gestisci sconti generici cliente con sconti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_scongenex { get; set; } = null!;

    public short tb_maxlendesart { get; set; }

    /// <summary>
    /// Numero di decimali da utilizzare sui prezzi unitari/listini (da 0 a 4)
    /// </summary>
    public short tb_decsuprzun { get; set; }

    /// <summary>
    /// Numero di decimali da utilizzare sui prezzi unitari/listini in valuta (da 0 a 4)
    /// </summary>
    public short tb_decsuprzunval { get; set; }

    /// <summary>
    /// Numero di decimali da utilizzare sulle quantità (da 0 a 6) 
    /// </summary>
    public short tb_decsuqta { get; set; }

    /// <summary>
    /// Abilita i modelli documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modellidoc { get; set; } = null!;

    /// <summary>
    /// L&apos;evasione dei modelli lavora per esclusione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_moddocevasescl { get; set; } = null!;

    /// <summary>
    /// Gestisci sconto C - cliente / famiglia articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattascc0 { get; set; } = null!;

    /// <summary>
    /// Lunghezza versione distinta
    /// </summary>
    public short tb_disbasverslen { get; set; }

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_16 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_17 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_18 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_19 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_20 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_21 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_22 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_23 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_24 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_25 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_26 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_27 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_28 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_29 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2_30 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_1 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_2 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_3 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_4 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_5 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_6 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_7 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_8 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_9 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_10 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_11 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_12 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_13 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_14 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_15 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_16 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_17 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_18 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_19 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_20 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_21 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 7
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_22 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 8
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_23 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 9
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_24 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 10
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_25 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_26 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 12
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_27 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 13
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_28 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_29 { get; set; } = null!;

    /// <summary>
    /// Presenza modulo 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_modsup2ext_30 { get; set; } = null!;

    /// <summary>
    /// Priorità sconto tipo &apos;C&apos;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tb_priorscontc { get; set; } = null!;

    /// <summary>
    /// Gestione Sconti comulativi\sostitutivi su Gaps
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flscgapscumsos { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 1 su Gaps
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattagapssc1 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 2 su Gaps
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattagapssc2 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 3 su Gaps
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattagapssc3 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 4 su Gaps
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattagapssc4 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 5 su Gaps
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattagapssc5 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto 6 su Gaps
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattagapssc6 { get; set; } = null!;

    /// <summary>
    /// Tipo Gestione Sconto a valore su Gaps
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_trattagapsscv { get; set; } = null!;
}
